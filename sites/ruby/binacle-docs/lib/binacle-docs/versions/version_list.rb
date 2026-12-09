# frozen_string_literal: true

module Binacle
  module Docs
    module Versions
      # What versions.yml says: the current version, and the list, newest first.
      class VersionList
        # What every entry carries, beside its id.
        KEYS = %w[url_segment label version_tag].freeze

        attr_reader :current

        def initialize(site)
          list = site.data.dig('versions', 'list')
          list = [] unless list.is_a?(Array)
          @entries = list.select { |entry| entry.is_a?(Hash) && entry['id'] }
          @by_id = @entries.to_h { |entry| [entry['id'].to_s, entry] }
          @current = site.data.dig('versions', 'current').to_s
        end

        def ids
          @entries.map { |entry| entry['id'].to_s }
        end

        def entry(id)
          @by_id.fetch(id).transform_values(&:to_s)
        end

        def segments
          @by_id.transform_values { |entry| entry['url_segment']&.to_s }.compact
        end

        # The folder listed right after current. The list is newest first, so that is the line current grew out of.
        def previous
          position = ids.index(@current)
          position && ids[position + 1]
        end

        def check(folders)
          check_current(folders.sort)
          folders.each { |folder| check_entry(folder) }
        end

        # For the version list and the selector: each entry learns where its index renders, so no template builds
        # a url from an id.
        def stamp_urls(pages)
          @entries.each do |entry|
            index = pages.index_of(entry['id'].to_s)
            entry['url'] ||= index.url unless index.nil?
          end
        end

        private

        # Raising rather than skipping: a current that matches nothing would noindex the whole site, silently.
        def check_current(folders)
          raise Error, "versions current is not set, and the site has #{folders.join(', ')}" if @current.empty?
          return if folders.include?(@current)

          raise Error, "versions current is #{@current.inspect}, which is not one of #{folders.join(', ')}"
        end

        # Every version folder has a list entry, and every entry carries all of KEYS - nothing is derived. A
        # folder without one would print a pull command with nothing after the colon, or a nameless selector row.
        def check_entry(folder)
          entry = @by_id[folder]
          raise Error, "versions list has no entry for #{folder}; it has #{@by_id.keys.sort.join(', ')}" if entry.nil?

          missing = KEYS.reject { |key| entry[key] }
          raise Error, "versions list entry #{folder} has no #{missing.join(', ')}" unless missing.empty?
        end
      end
    end
  end
end
